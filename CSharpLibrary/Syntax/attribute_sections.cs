//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule attribute-sections
	//

	[DataContract]
	public class	attribute_sections : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule attribute-sections
		public enum production_kind : ushort	// enumerated production(s) of syntax rule attribute-sections
		{
			g_attribute_sections_1 = 1,	// attribute-section

			g_attribute_sections_2 = 2,	// attribute-sections attribute-section

		};
		#endregion
		#region production markers associated with the syntax rule attribute-sections

		// markers associated with production: attribute-sections -> attribute-section

		public enum production_marker_1 : ushort
		{
			m_attribute_section,
			final
		};

		// markers associated with production: attribute-sections -> attribute-sections attribute-section

		public enum production_marker_2 : ushort
		{
			m_attribute_sections,
			m_attribute_section,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule attribute-sections

		// Constructor declaration(s) associated with production(s) of syntax rule attribute-sections

		//
		// Constructor associated with the following production(s)
		// attribute-sections -> attribute-section

		//

		public attribute_sections (attribute_section p_attribute_section) : base ((uint) ProductionID._attribute_sections_ID, (uint) production_kind.g_attribute_sections_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_attribute_section = p_attribute_section;
		}

		//
		// Constructor associated with the following production(s)
		// attribute-sections -> attribute-sections attribute-section

		//

		public attribute_sections (attribute_sections p_attribute_sections, attribute_section p_attribute_section) : base ((uint) ProductionID._attribute_sections_ID, (uint) production_kind.g_attribute_sections_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_attribute_sections = p_attribute_sections;
			children[1] = m_attribute_section = p_attribute_section;
		}

		public attribute_sections () { }

		// Copy constructor

		public attribute_sections (attribute_sections p_attribute_sections) : base (p_attribute_sections.id, p_attribute_sections.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_attribute_sections.appInfo;
			switch ((production_kind) p_attribute_sections.kind)
			{
				case production_kind.g_attribute_sections_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_attribute_section = (p_attribute_sections.m_attribute_section != null) ? new attribute_section (p_attribute_sections.m_attribute_section) : null) != null) m_attribute_section.parent = this;
					break;
				case production_kind.g_attribute_sections_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_attribute_sections = (p_attribute_sections.m_attribute_sections != null) ? new attribute_sections (p_attribute_sections.m_attribute_sections) : null) != null) m_attribute_sections.parent = this;
					if ((children [1] = m_attribute_section = (p_attribute_sections.m_attribute_section != null) ? new attribute_section (p_attribute_sections.m_attribute_section) : null) != null) m_attribute_section.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "attribute_sections" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new attribute_sections (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_attribute_section?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule attribute-sections

		// Content changing function(s) associated with production(s) of syntax rule attribute-sections

		//
		// Content changing function associated with following production(s)
		// attribute-sections -> attribute-section

		//

		public void change(attribute_section p_attribute_section)
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_sections_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_attribute_section = p_attribute_section;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// attribute-sections -> attribute-sections attribute-section

		//

		public void change(attribute_sections p_attribute_sections, attribute_section p_attribute_section)
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_sections_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_attribute_sections = p_attribute_sections;
			children [1] = m_attribute_section = p_attribute_section;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule attribute-sections
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_attribute_section != null) && node.m_attribute_section.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule attribute-sections

		//
		// emit production tree node associated with any production of syntax rule attribute-sections
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_attribute_sections_1:
						// emit syntax tree node associated with production
						// attribute-sections: attribute-section

						s += " " + node.m_attribute_section.Emit (depth - 1);
						break;
					case production_kind.g_attribute_sections_2:
						// emit syntax tree node associated with production
						// attribute-sections: attribute-sections attribute-section

						s += " " + node.m_attribute_section.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule attribute-sections
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "attribute_sections (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_attribute_sections_1:
						// emit syntax tree node associated with production
						// attribute-sections: attribute-section

						str += node.m_attribute_section.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_attribute_sections_2:
						// emit syntax tree node associated with production
						// attribute-sections: attribute-sections attribute-section

						str += ' ';
						str += node.m_attribute_section.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule attribute-sections

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-sections with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					attribute_sections.production_kind kind = (attribute_sections.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case attribute_sections.production_kind.g_attribute_sections_1:
							// traverse syntax tree node associated with production
							// attribute-sections: attribute-section

							node.m_attribute_section.Visit (visitor, appData);
							break;
						case attribute_sections.production_kind.g_attribute_sections_2:
							// traverse syntax tree node associated with production
							// attribute-sections: attribute-sections attribute-section

							node.m_attribute_section.Visit (visitor, appData);
							break;
						}
					visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node, appData);
					return null;
				});
			visitor (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) this.kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			for (attribute_sections node = this; node != null; node = node.m_attribute_sections)
			{
				node.parent = parent;
				node.m_attribute_section?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule attribute-sections
		//

		public void _init ()
		{
			m_attribute_section = null;
			m_attribute_sections = null;
		}

		public delegate object IteratorDelegate (attribute_sections p_attribute_sections, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<attribute_sections> stack = new Stack<attribute_sections> ();
			attribute_sections p_attribute_sections;
			for (p_attribute_sections = this; p_attribute_sections != null; p_attribute_sections = p_attribute_sections.m_attribute_sections)
				stack.Push (p_attribute_sections);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule attribute-sections

		// counter of all nodes associated with syntax rule attribute-sections
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule attribute-sections
		[DataMember (Name = "m_attribute_section")] public attribute_section m_attribute_section { get; private set; }
		[DataMember (Name = "m_attribute_sections")] public attribute_sections m_attribute_sections { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule attribute-sections

		// delegate function (callback) prototype associated with syntax rule attribute-sections
		public delegate bool attribute_sections_Callback (SyntaxTreeCallbackReason reason, attribute_sections.production_kind kind, attribute_sections p_attribute_sections);

		// event associated with syntax rule attribute-sections
		public event attribute_sections_Callback attribute_sections_Event;

		// event trigger associated with syntax rule attribute-sections
		public bool Raise_attribute_sections_Event (SyntaxTreeCallbackReason reason, attribute_sections.production_kind kind, attribute_sections p_attribute_sections)
		{
			bool? status = attribute_sections_Event?.Invoke (reason, kind, p_attribute_sections);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule attribute-sections
		//
		// traverse syntax tree node associated with any production of syntax rule attribute-sections
		//

		public void Traverse (attribute_sections p_attribute_sections)
		{
			if (p_attribute_sections.isLocked())
				return;
			if (Raise_attribute_sections_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (attribute_sections.production_kind) p_attribute_sections.kind, p_attribute_sections))
				p_attribute_sections.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					attribute_sections.production_kind kind = (attribute_sections.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_attribute_sections_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case attribute_sections.production_kind.g_attribute_sections_1:
								// traverse syntax tree node associated with production
								// attribute-sections: attribute-section

								if (Raise_attribute_sections_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_attribute_section);
								node.turn_inc ();
								Raise_attribute_sections_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case attribute_sections.production_kind.g_attribute_sections_2:
								// traverse syntax tree node associated with production
								// attribute-sections: attribute-sections attribute-section

								if (Raise_attribute_sections_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_attribute_sections_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_attribute_section);
								node.turn_inc ();
								Raise_attribute_sections_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_attribute_sections_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_attribute_sections_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (attribute_sections.production_kind) p_attribute_sections.kind, p_attribute_sections);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-sections
		//

		public void TraverseCommon (attribute_sections p_attribute_sections)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_attribute_sections.kind, p_attribute_sections))
				p_attribute_sections.Iterate (null, (node, appData) =>
				{
					attribute_sections.production_kind kind = (attribute_sections.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case attribute_sections.production_kind.g_attribute_sections_1:
							// traverse syntax tree node associated with production
							// attribute-sections: attribute-section

							TraverseCommon (node.m_attribute_section);
							break;
						case attribute_sections.production_kind.g_attribute_sections_2:
							// traverse syntax tree node associated with production
							// attribute-sections: attribute-sections attribute-section

							TraverseCommon (node.m_attribute_section);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_attribute_sections.kind, p_attribute_sections);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule attribute-sections

		//
		// create syntax tree node associated with production
		// attribute-sections: attribute-section

		//

		public attribute_sections attribute_sections_1 (attribute_section p_attribute_section)
		{
			attribute_sections p_attribute_sections_ref = new attribute_sections(p_attribute_section);
			p_attribute_section.parent = p_attribute_sections_ref;
			Raise_attribute_sections_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_sections.production_kind.g_attribute_sections_1, p_attribute_sections_ref);
			return p_attribute_sections_ref;
		}

		//
		// create syntax tree node associated with production
		// attribute-sections: attribute-sections attribute-section

		//

		public attribute_sections attribute_sections_2 (attribute_sections p_attribute_sections, attribute_section p_attribute_section)
		{
			attribute_sections p_attribute_sections_ref = new attribute_sections(p_attribute_sections, p_attribute_section);
			p_attribute_sections.parent = p_attribute_sections_ref;
			p_attribute_section.parent = p_attribute_sections_ref;
			Raise_attribute_sections_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_sections.production_kind.g_attribute_sections_2, p_attribute_sections_ref);
			return p_attribute_sections_ref;
		}
		#endregion
	};
}
