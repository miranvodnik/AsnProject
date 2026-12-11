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
	// class associated with syntax rule switch-section
	//

	[DataContract]
	public class	switch_section : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule switch-section
		public enum production_kind : ushort	// enumerated production(s) of syntax rule switch-section
		{
			g_switch_section_1 = 1,	// switch-labels statement-list

		};
		#endregion
		#region production markers associated with the syntax rule switch-section

		// markers associated with production: switch-section -> switch-labels statement-list

		public enum production_marker_1 : ushort
		{
			m_switch_labels,
			m_statement_list,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule switch-section

		// Constructor declaration(s) associated with production(s) of syntax rule switch-section

		//
		// Constructor associated with the following production(s)
		// switch-section -> switch-labels statement-list

		//

		public switch_section (switch_labels p_switch_labels, statement_list p_statement_list) : base ((uint) ProductionID._switch_section_ID, (uint) production_kind.g_switch_section_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_switch_labels = p_switch_labels;
			children[1] = m_statement_list = p_statement_list;
		}

		public switch_section () { }

		// Copy constructor

		public switch_section (switch_section p_switch_section) : base (p_switch_section.id, p_switch_section.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_switch_section.appInfo;
			switch ((production_kind) p_switch_section.kind)
			{
				case production_kind.g_switch_section_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_switch_labels = (p_switch_section.m_switch_labels != null) ? new switch_labels (p_switch_section.m_switch_labels) : null) != null) m_switch_labels.parent = this;
					if ((children [1] = m_statement_list = (p_switch_section.m_statement_list != null) ? new statement_list (p_switch_section.m_statement_list) : null) != null) m_statement_list.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "switch_section" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new switch_section (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_switch_labels?.Dispose ();
			m_statement_list?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule switch-section

		// Content changing function(s) associated with production(s) of syntax rule switch-section

		//
		// Content changing function associated with following production(s)
		// switch-section -> switch-labels statement-list

		//

		public void change(switch_labels p_switch_labels, statement_list p_statement_list)
		{
			_init ();
			this.kind = (uint) production_kind.g_switch_section_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_switch_labels = p_switch_labels;
			children [1] = m_statement_list = p_statement_list;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule switch-section
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_switch_labels != null) && m_switch_labels.checkInclusion (element) ||
				(m_statement_list != null) && m_statement_list.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule switch-section

		//
		// emit production tree node associated with any production of syntax rule switch-section
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_switch_section_1:
					// emit syntax tree node associated with production
					// switch-section: switch-labels statement-list

					s += m_switch_labels.Emit (depth - 1);
					s += " ";
					s += m_statement_list.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule switch-section
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "switch_section (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_switch_section_1:
					// emit syntax tree node associated with production
					// switch-section: switch-labels statement-list

					s += m_switch_labels.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_statement_list.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule switch-section

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule switch-section with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			switch_section.production_kind kind = (switch_section.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case switch_section.production_kind.g_switch_section_1:
					// traverse syntax tree node associated with production
					// switch-section: switch-labels statement-list

						m_switch_labels.Visit (visitor, appData);
						m_statement_list.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_switch_labels?.reparent (this);
			m_statement_list?.reparent (this);
		}

		//
		// initialize object associated with syntax rule switch-section
		//

		public void _init ()
		{
			m_switch_labels = null;
			m_statement_list = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule switch-section

		// counter of all nodes associated with syntax rule switch-section
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule switch-section
		[DataMember (Name = "m_switch_labels")] public switch_labels m_switch_labels { get; private set; }
		[DataMember (Name = "m_statement_list")] public statement_list m_statement_list { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule switch-section

		// delegate function (callback) prototype associated with syntax rule switch-section
		public delegate bool switch_section_Callback (SyntaxTreeCallbackReason reason, switch_section.production_kind kind, switch_section p_switch_section);

		// event associated with syntax rule switch-section
		public event switch_section_Callback switch_section_Event;

		// event trigger associated with syntax rule switch-section
		public bool Raise_switch_section_Event (SyntaxTreeCallbackReason reason, switch_section.production_kind kind, switch_section p_switch_section)
		{
			bool? status = switch_section_Event?.Invoke (reason, kind, p_switch_section);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule switch-section
		//
		// traverse syntax tree node associated with any production of syntax rule switch-section
		//

		public void Traverse (switch_section p_switch_section)
		{
			if (p_switch_section.isLocked())
				return;
			p_switch_section.dolock();
			switch_section.production_kind kind = (switch_section.production_kind) p_switch_section.kind;
			p_switch_section.turn_reset ();
			if (Raise_switch_section_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_switch_section))
			switch (kind)
			{
				case switch_section.production_kind.g_switch_section_1:
					// traverse syntax tree node associated with production
					// switch-section: switch-labels statement-list

					if (Raise_switch_section_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_switch_section))
						Traverse (p_switch_section.m_switch_labels);
					p_switch_section.turn_inc ();
					if (Raise_switch_section_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_switch_section))
						Traverse (p_switch_section.m_statement_list);
					p_switch_section.turn_inc ();
					Raise_switch_section_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_switch_section);
				break;
			}
			Raise_switch_section_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_switch_section);
			p_switch_section.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule switch-section
		//

		public void TraverseCommon (switch_section p_switch_section)
		{
			switch_section.production_kind kind = (switch_section.production_kind) p_switch_section.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_switch_section))
			switch (kind)
			{
				case switch_section.production_kind.g_switch_section_1:
					// traverse syntax tree node associated with production
					// switch-section: switch-labels statement-list

						TraverseCommon (p_switch_section.m_switch_labels);
						TraverseCommon (p_switch_section.m_statement_list);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_switch_section);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule switch-section

		//
		// create syntax tree node associated with production
		// switch-section: switch-labels statement-list

		//

		public switch_section switch_section_1 (switch_labels p_switch_labels, statement_list p_statement_list)
		{
			switch_section p_switch_section_ref = new switch_section(p_switch_labels, p_statement_list);
			p_switch_labels.parent = p_switch_section_ref;
			p_statement_list.parent = p_switch_section_ref;
			Raise_switch_section_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, switch_section.production_kind.g_switch_section_1, p_switch_section_ref);
			return p_switch_section_ref;
		}
		#endregion
	};
}
