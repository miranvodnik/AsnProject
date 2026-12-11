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
	// class associated with syntax rule switch-sections
	//

	[DataContract]
	public class	switch_sections : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule switch-sections
		public enum production_kind : ushort	// enumerated production(s) of syntax rule switch-sections
		{
			g_switch_sections_1 = 1,	// switch-section

			g_switch_sections_2 = 2,	// switch-sections switch-section

		};
		#endregion
		#region production markers associated with the syntax rule switch-sections

		// markers associated with production: switch-sections -> switch-section

		public enum production_marker_1 : ushort
		{
			m_switch_section,
			final
		};

		// markers associated with production: switch-sections -> switch-sections switch-section

		public enum production_marker_2 : ushort
		{
			m_switch_sections,
			m_switch_section,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule switch-sections

		// Constructor declaration(s) associated with production(s) of syntax rule switch-sections

		//
		// Constructor associated with the following production(s)
		// switch-sections -> switch-section

		//

		public switch_sections (switch_section p_switch_section) : base ((uint) ProductionID._switch_sections_ID, (uint) production_kind.g_switch_sections_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_switch_section = p_switch_section;
		}

		//
		// Constructor associated with the following production(s)
		// switch-sections -> switch-sections switch-section

		//

		public switch_sections (switch_sections p_switch_sections, switch_section p_switch_section) : base ((uint) ProductionID._switch_sections_ID, (uint) production_kind.g_switch_sections_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_switch_sections = p_switch_sections;
			children[1] = m_switch_section = p_switch_section;
		}

		public switch_sections () { }

		// Copy constructor

		public switch_sections (switch_sections p_switch_sections) : base (p_switch_sections.id, p_switch_sections.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_switch_sections.appInfo;
			switch ((production_kind) p_switch_sections.kind)
			{
				case production_kind.g_switch_sections_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_switch_section = (p_switch_sections.m_switch_section != null) ? new switch_section (p_switch_sections.m_switch_section) : null) != null) m_switch_section.parent = this;
					break;
				case production_kind.g_switch_sections_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_switch_sections = (p_switch_sections.m_switch_sections != null) ? new switch_sections (p_switch_sections.m_switch_sections) : null) != null) m_switch_sections.parent = this;
					if ((children [1] = m_switch_section = (p_switch_sections.m_switch_section != null) ? new switch_section (p_switch_sections.m_switch_section) : null) != null) m_switch_section.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "switch_sections" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new switch_sections (this); }

		// Destructor

		public new void Dispose ()
		{
			Iterate (null, (node, appData) =>
			{
				--g_counter;

				node.m_switch_section?.Dispose ();

				node._init ();

				return null;
			});
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule switch-sections

		// Content changing function(s) associated with production(s) of syntax rule switch-sections

		//
		// Content changing function associated with following production(s)
		// switch-sections -> switch-section

		//

		public void change(switch_section p_switch_section)
		{
			_init ();
			this.kind = (uint) production_kind.g_switch_sections_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_switch_section = p_switch_section;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// switch-sections -> switch-sections switch-section

		//

		public void change(switch_sections p_switch_sections, switch_section p_switch_section)
		{
			_init ();
			this.kind = (uint) production_kind.g_switch_sections_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_switch_sections = p_switch_sections;
			children [1] = m_switch_section = p_switch_section;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule switch-sections
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return (element == this) || (bool) Iterate (false, (node, appData) =>
			{
				return
					(bool) appData ||
					(node.m_switch_section != null) && node.m_switch_section.checkInclusion (element) ||
					false;
			});
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule switch-sections

		//
		// emit production tree node associated with any production of syntax rule switch-sections
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
				Iterate (null, (node, appData) =>
				{
					switch ((production_kind) node.kind)
					{
					case production_kind.g_switch_sections_1:
						// emit syntax tree node associated with production
						// switch-sections: switch-section

						s += " " + node.m_switch_section.Emit (depth - 1);
						break;
					case production_kind.g_switch_sections_2:
						// emit syntax tree node associated with production
						// switch-sections: switch-sections switch-section

						s += " " + node.m_switch_section.Emit (depth - 1);
						break;
					}
					return null;
				});
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule switch-sections
		//

		public override string EmitProductionTree (int depth)
		{
			return (depth != 0) ?
				(string) Iterate ("", (node, appData) =>
				{
					string str = "switch_sections (" + (string) appData;
					switch ((production_kind) node.kind)
					{
					case production_kind.g_switch_sections_1:
						// emit syntax tree node associated with production
						// switch-sections: switch-section

						str += node.m_switch_section.EmitProductionTree (depth - 1);
						break;
					case production_kind.g_switch_sections_2:
						// emit syntax tree node associated with production
						// switch-sections: switch-sections switch-section

						str += ' ';
						str += node.m_switch_section.EmitProductionTree (depth - 1);
						break;
					}
					return str + ")";
				}) : "";
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule switch-sections

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule switch-sections with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if (visitor (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) this.kind, this, appData))
				Iterate (null, (node, data) =>
				{
					switch_sections.production_kind kind = (switch_sections.production_kind) node.kind;
					if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node, appData))
						switch (kind)
						{
						case switch_sections.production_kind.g_switch_sections_1:
							// traverse syntax tree node associated with production
							// switch-sections: switch-section

							node.m_switch_section.Visit (visitor, appData);
							break;
						case switch_sections.production_kind.g_switch_sections_2:
							// traverse syntax tree node associated with production
							// switch-sections: switch-sections switch-section

							node.m_switch_section.Visit (visitor, appData);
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
			for (switch_sections node = this; node != null; node = node.m_switch_sections)
			{
				node.parent = parent;
				node.m_switch_section?.reparent (parent);
				parent = node;
			}
		}

		//
		// initialize object associated with syntax rule switch-sections
		//

		public void _init ()
		{
			m_switch_section = null;
			m_switch_sections = null;
		}

		public delegate object IteratorDelegate (switch_sections p_switch_sections, object appData);

		public object Iterate (object appData, IteratorDelegate iteratorDelegate)
		{
			Stack<switch_sections> stack = new Stack<switch_sections> ();
			switch_sections p_switch_sections;
			for (p_switch_sections = this; p_switch_sections != null; p_switch_sections = p_switch_sections.m_switch_sections)
				stack.Push (p_switch_sections);
			foreach (var node in stack)
				appData = iteratorDelegate (node, appData);
			return appData;
		}
		#endregion
		#region Fields and properties associated with the syntax rule switch-sections

		// counter of all nodes associated with syntax rule switch-sections
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule switch-sections
		[DataMember (Name = "m_switch_section")] public switch_section m_switch_section { get; private set; }
		[DataMember (Name = "m_switch_sections")] public switch_sections m_switch_sections { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule switch-sections

		// delegate function (callback) prototype associated with syntax rule switch-sections
		public delegate bool switch_sections_Callback (SyntaxTreeCallbackReason reason, switch_sections.production_kind kind, switch_sections p_switch_sections);

		// event associated with syntax rule switch-sections
		public event switch_sections_Callback switch_sections_Event;

		// event trigger associated with syntax rule switch-sections
		public bool Raise_switch_sections_Event (SyntaxTreeCallbackReason reason, switch_sections.production_kind kind, switch_sections p_switch_sections)
		{
			bool? status = switch_sections_Event?.Invoke (reason, kind, p_switch_sections);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule switch-sections
		//
		// traverse syntax tree node associated with any production of syntax rule switch-sections
		//

		public void Traverse (switch_sections p_switch_sections)
		{
			if (p_switch_sections.isLocked())
				return;
			if (Raise_switch_sections_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (switch_sections.production_kind) p_switch_sections.kind, p_switch_sections))
				p_switch_sections.Iterate (null, (node, appData) =>
				{
					if (node.isLocked())
						return null;
					node.dolock();
					switch_sections.production_kind kind = (switch_sections.production_kind) node.kind;
					node.turn_reset ();
					if (Raise_switch_sections_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, node))
						switch (kind)
						{
							case switch_sections.production_kind.g_switch_sections_1:
								// traverse syntax tree node associated with production
								// switch-sections: switch-section

								if (Raise_switch_sections_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_switch_section);
								node.turn_inc ();
								Raise_switch_sections_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
							case switch_sections.production_kind.g_switch_sections_2:
								// traverse syntax tree node associated with production
								// switch-sections: switch-sections switch-section

								if (Raise_switch_sections_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									;
								node.turn_inc ();
								if (Raise_switch_sections_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node))
									Traverse (node.m_switch_section);
								node.turn_inc ();
								Raise_switch_sections_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, node);
							break;
						}
					Raise_switch_sections_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, node);
					node.unlock();
					return null;
				});
			Raise_switch_sections_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (switch_sections.production_kind) p_switch_sections.kind, p_switch_sections);
		}

		//
		// traverse syntax tree node associated with any production of syntax rule switch-sections
		//

		public void TraverseCommon (switch_sections p_switch_sections)
		{
			if (Raise_Common_Event (SyntaxTreeCallbackReason.IterationPrologueCallbackReason, (int) p_switch_sections.kind, p_switch_sections))
				p_switch_sections.Iterate (null, (node, appData) =>
				{
					switch_sections.production_kind kind = (switch_sections.production_kind) node.kind;
					if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, node))
						switch (kind)
						{
						case switch_sections.production_kind.g_switch_sections_1:
							// traverse syntax tree node associated with production
							// switch-sections: switch-section

							TraverseCommon (node.m_switch_section);
							break;
						case switch_sections.production_kind.g_switch_sections_2:
							// traverse syntax tree node associated with production
							// switch-sections: switch-sections switch-section

							TraverseCommon (node.m_switch_section);
							break;
						}
					Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, node);
					return null;
				});
			Raise_Common_Event (SyntaxTreeCallbackReason.IterationEpilogueCallbackReason, (int) p_switch_sections.kind, p_switch_sections);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule switch-sections

		//
		// create syntax tree node associated with production
		// switch-sections: switch-section

		//

		public switch_sections switch_sections_1 (switch_section p_switch_section)
		{
			switch_sections p_switch_sections_ref = new switch_sections(p_switch_section);
			p_switch_section.parent = p_switch_sections_ref;
			Raise_switch_sections_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, switch_sections.production_kind.g_switch_sections_1, p_switch_sections_ref);
			return p_switch_sections_ref;
		}

		//
		// create syntax tree node associated with production
		// switch-sections: switch-sections switch-section

		//

		public switch_sections switch_sections_2 (switch_sections p_switch_sections, switch_section p_switch_section)
		{
			switch_sections p_switch_sections_ref = new switch_sections(p_switch_sections, p_switch_section);
			p_switch_sections.parent = p_switch_sections_ref;
			p_switch_section.parent = p_switch_sections_ref;
			Raise_switch_sections_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, switch_sections.production_kind.g_switch_sections_2, p_switch_sections_ref);
			return p_switch_sections_ref;
		}
		#endregion
	};
}
