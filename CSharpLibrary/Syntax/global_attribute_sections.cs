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
	// class associated with syntax rule global-attribute-sections
	//

	[DataContract]
	public class	global_attribute_sections : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule global-attribute-sections
		public enum production_kind : ushort	// enumerated production(s) of syntax rule global-attribute-sections
		{
			g_global_attribute_sections_1 = 1,	// global-attribute-section

			g_global_attribute_sections_2 = 2,	// global-attribute-sections global-attribute-section

		};
		#endregion
		#region production markers associated with the syntax rule global-attribute-sections

		// markers associated with production: global-attribute-sections -> global-attribute-section

		public enum production_marker_1 : ushort
		{
			m_global_attribute_section,
			final
		};

		// markers associated with production: global-attribute-sections -> global-attribute-sections global-attribute-section

		public enum production_marker_2 : ushort
		{
			m_global_attribute_sections,
			m_global_attribute_section,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule global-attribute-sections

		// Constructor declaration(s) associated with production(s) of syntax rule global-attribute-sections

		//
		// Constructor associated with the following production(s)
		// global-attribute-sections -> global-attribute-section

		//

		public global_attribute_sections (global_attribute_section p_global_attribute_section) : base ((uint) ProductionID._global_attribute_sections_ID, (uint) production_kind.g_global_attribute_sections_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_global_attribute_section = p_global_attribute_section;
		}

		//
		// Constructor associated with the following production(s)
		// global-attribute-sections -> global-attribute-sections global-attribute-section

		//

		public global_attribute_sections (global_attribute_sections p_global_attribute_sections, global_attribute_section p_global_attribute_section) : base ((uint) ProductionID._global_attribute_sections_ID, (uint) production_kind.g_global_attribute_sections_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_global_attribute_sections = p_global_attribute_sections;
			children[1] = m_global_attribute_section = p_global_attribute_section;
		}

		public global_attribute_sections () { }

		// Copy constructor

		public global_attribute_sections (global_attribute_sections p_global_attribute_sections) : base (p_global_attribute_sections.id, p_global_attribute_sections.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_global_attribute_sections.appInfo;
			switch ((production_kind) p_global_attribute_sections.kind)
			{
				case production_kind.g_global_attribute_sections_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_global_attribute_section = (p_global_attribute_sections.m_global_attribute_section != null) ? new global_attribute_section (p_global_attribute_sections.m_global_attribute_section) : null) != null) m_global_attribute_section.parent = this;
					break;
				case production_kind.g_global_attribute_sections_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_global_attribute_sections = (p_global_attribute_sections.m_global_attribute_sections != null) ? new global_attribute_sections (p_global_attribute_sections.m_global_attribute_sections) : null) != null) m_global_attribute_sections.parent = this;
					if ((children [1] = m_global_attribute_section = (p_global_attribute_sections.m_global_attribute_section != null) ? new global_attribute_section (p_global_attribute_sections.m_global_attribute_section) : null) != null) m_global_attribute_section.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "global_attribute_sections" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new global_attribute_sections (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_global_attribute_section?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule global-attribute-sections

		// Content changing function(s) associated with production(s) of syntax rule global-attribute-sections

		//
		// Content changing function associated with following production(s)
		// global-attribute-sections -> global-attribute-section

		//

		public void change(global_attribute_section p_global_attribute_section)
		{
			_init ();
			this.kind = (uint) production_kind.g_global_attribute_sections_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_global_attribute_section = p_global_attribute_section;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// global-attribute-sections -> global-attribute-sections global-attribute-section

		//

		public void change(global_attribute_sections p_global_attribute_sections, global_attribute_section p_global_attribute_section)
		{
			_init ();
			this.kind = (uint) production_kind.g_global_attribute_sections_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_global_attribute_sections = p_global_attribute_sections;
			children [1] = m_global_attribute_section = p_global_attribute_section;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule global-attribute-sections
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_global_attribute_section != null) && node.m_global_attribute_section.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule global-attribute-sections

		//
		// emit production tree node associated with any production of syntax rule global-attribute-sections
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_global_attribute_sections_1:
						// emit syntax tree node associated with production
						// global-attribute-sections: global-attribute-section

						s += " " + node.m_global_attribute_section.Emit (depth - 1);
						break;
					case production_kind.g_global_attribute_sections_2:
						// emit syntax tree node associated with production
						// global-attribute-sections: global-attribute-sections global-attribute-section

						s += " " + node.m_global_attribute_section.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule global-attribute-sections
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "global_attribute_sections (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_global_attribute_sections_1:
						// emit syntax tree node associated with production
						// global-attribute-sections: global-attribute-section

						str += node.m_global_attribute_section.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_global_attribute_sections_2:
						// emit syntax tree node associated with production
						// global-attribute-sections: global-attribute-sections global-attribute-section

						str += ' ';
						str += node.m_global_attribute_section.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule global-attribute-sections

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule global-attribute-sections with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					global_attribute_sections.production_kind kind = (global_attribute_sections.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case global_attribute_sections.production_kind.g_global_attribute_sections_1:
							// traverse syntax tree node associated with production
							// global-attribute-sections: global-attribute-section

							node.m_global_attribute_section.Visit (visitor, appData);
							break;
						case global_attribute_sections.production_kind.g_global_attribute_sections_2:
							// traverse syntax tree node associated with production
							// global-attribute-sections: global-attribute-sections global-attribute-section

							node.m_global_attribute_section.Visit (visitor, appData);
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
			for (global_attribute_sections node = this; node != null; node = node.m_global_attribute_sections)
			{
				node.parent = parent;
				node.m_global_attribute_section?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule global-attribute-sections
		//

		public void _init ()
		{
			m_global_attribute_section = null;
			m_global_attribute_sections = null;
		}

		public delegate object IteratorDelegate (global_attribute_sections p_global_attribute_sections, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<global_attribute_sections> stack = new Stack<global_attribute_sections> ();
			global_attribute_sections p_global_attribute_sections;
			for (p_global_attribute_sections = this; p_global_attribute_sections != null; p_global_attribute_sections = p_global_attribute_sections.m_global_attribute_sections)
				stack.Push (p_global_attribute_sections);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule global-attribute-sections

		// counter of all nodes associated with syntax rule global-attribute-sections
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule global-attribute-sections
		[DataMember (Name = "m_global_attribute_section")] public global_attribute_section m_global_attribute_section { get; private set; }
		[DataMember (Name = "m_global_attribute_sections")] public global_attribute_sections m_global_attribute_sections { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule global-attribute-sections

		// delegate function (callback) prototype associated with syntax rule global-attribute-sections
		public delegate bool global_attribute_sections_Callback (SyntaxTreeCallbackReason reason, global_attribute_sections.production_kind kind, global_attribute_sections p_global_attribute_sections);

		// event associated with syntax rule global-attribute-sections
		public event global_attribute_sections_Callback global_attribute_sections_Event;

		// event trigger associated with syntax rule global-attribute-sections
		public bool Raise_global_attribute_sections_Event (SyntaxTreeCallbackReason reason, global_attribute_sections.production_kind kind, global_attribute_sections p_global_attribute_sections)
		{
			bool? status = global_attribute_sections_Event?.Invoke (reason, kind, p_global_attribute_sections);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule global-attribute-sections
		//
		// traverse syntax tree node associated with any production of syntax rule global-attribute-sections
		//

		public void Traverse (global_attribute_sections p_global_attribute_sections)
		{
			if (p_global_attribute_sections.isLocked())
				return;
			if (Raise_global_attribute_sections_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (global_attribute_sections.production_kind) p_global_attribute_sections.kind, p_global_attribute_sections))
				p_global_attribute_sections.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					global_attribute_sections.production_kind kind = (global_attribute_sections.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_global_attribute_sections_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case global_attribute_sections.production_kind.g_global_attribute_sections_1:
								// traverse syntax tree node associated with production
								// global-attribute-sections: global-attribute-section

								if (Raise_global_attribute_sections_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_global_attribute_section);
								node.turn_inc ();
								Raise_global_attribute_sections_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case global_attribute_sections.production_kind.g_global_attribute_sections_2:
								// traverse syntax tree node associated with production
								// global-attribute-sections: global-attribute-sections global-attribute-section

								if (Raise_global_attribute_sections_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_global_attribute_sections_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_global_attribute_section);
								node.turn_inc ();
								Raise_global_attribute_sections_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_global_attribute_sections_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_global_attribute_sections_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (global_attribute_sections.production_kind) p_global_attribute_sections.kind, p_global_attribute_sections);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule global-attribute-sections
		//

		public void TraverseCommon (global_attribute_sections p_global_attribute_sections)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_global_attribute_sections.kind, p_global_attribute_sections))
				p_global_attribute_sections.Iterate (null, (node, appData) =>
				{
					global_attribute_sections.production_kind kind = (global_attribute_sections.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case global_attribute_sections.production_kind.g_global_attribute_sections_1:
							// traverse syntax tree node associated with production
							// global-attribute-sections: global-attribute-section

							TraverseCommon (node.m_global_attribute_section);
							break;
						case global_attribute_sections.production_kind.g_global_attribute_sections_2:
							// traverse syntax tree node associated with production
							// global-attribute-sections: global-attribute-sections global-attribute-section

							TraverseCommon (node.m_global_attribute_section);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_global_attribute_sections.kind, p_global_attribute_sections);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule global-attribute-sections

		//
		// create syntax tree node associated with production
		// global-attribute-sections: global-attribute-section

		//

		public global_attribute_sections global_attribute_sections_1 (global_attribute_section p_global_attribute_section)
		{
			global_attribute_sections p_global_attribute_sections_ref = new global_attribute_sections(p_global_attribute_section);
			p_global_attribute_section.parent = p_global_attribute_sections_ref;
			Raise_global_attribute_sections_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, global_attribute_sections.production_kind.g_global_attribute_sections_1, p_global_attribute_sections_ref);
			return p_global_attribute_sections_ref;
		}

		//
		// create syntax tree node associated with production
		// global-attribute-sections: global-attribute-sections global-attribute-section

		//

		public global_attribute_sections global_attribute_sections_2 (global_attribute_sections p_global_attribute_sections, global_attribute_section p_global_attribute_section)
		{
			global_attribute_sections p_global_attribute_sections_ref = new global_attribute_sections(p_global_attribute_sections, p_global_attribute_section);
			p_global_attribute_sections.parent = p_global_attribute_sections_ref;
			p_global_attribute_section.parent = p_global_attribute_sections_ref;
			Raise_global_attribute_sections_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, global_attribute_sections.production_kind.g_global_attribute_sections_2, p_global_attribute_sections_ref);
			return p_global_attribute_sections_ref;
		}
		#endregion
	};
}
