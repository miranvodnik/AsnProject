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
	// class associated with syntax rule case-guard
	//

	[DataContract]
	public class	case_guard : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule case-guard
		public enum production_kind : ushort	// enumerated production(s) of syntax rule case-guard
		{
			g_case_guard_1 = 1,	// when expression

		};
		#endregion
		#region production markers associated with the syntax rule case-guard

		// markers associated with production: case-guard -> when expression

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule case-guard

		// Constructor declaration(s) associated with production(s) of syntax rule case-guard

		//
		// Constructor associated with the following production(s)
		// case-guard -> when expression

		//

		public case_guard (SyntaxTreeToken p_token, expression p_expression) : base ((uint) ProductionID._case_guard_ID, (uint) production_kind.g_case_guard_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_when = p_token;
			children[1] = m_expression = p_expression;
		}

		public case_guard () { }

		// Copy constructor

		public case_guard (case_guard p_case_guard) : base (p_case_guard.id, p_case_guard.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_case_guard.appInfo;
			switch ((production_kind) p_case_guard.kind)
			{
				case production_kind.g_case_guard_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_when = (p_case_guard.m_when != null) ? new SyntaxTreeToken (p_case_guard.m_when) : null) != null) m_when.parent = this;
					if ((children [1] = m_expression = (p_case_guard.m_expression != null) ? new expression (p_case_guard.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "case_guard" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new case_guard (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_when?.Dispose ();
			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule case-guard

		// Content changing function(s) associated with production(s) of syntax rule case-guard

		//
		// Content changing function associated with following production(s)
		// case-guard -> when expression

		//

		public void change(SyntaxTreeToken p_token, expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_case_guard_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_when = p_token;
			children [1] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule case-guard
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_when != null) && m_when.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule case-guard

		//
		// emit production tree node associated with any production of syntax rule case-guard
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_case_guard_1:
					// emit syntax tree node associated with production
					// case-guard: when expression

					s += m_when.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule case-guard
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "case_guard (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_case_guard_1:
					// emit syntax tree node associated with production
					// case-guard: when expression

					s += "when";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule case-guard

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule case-guard with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			case_guard.production_kind kind = (case_guard.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case case_guard.production_kind.g_case_guard_1:
					// traverse syntax tree node associated with production
					// case-guard: when expression

						m_when.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_when?.reparent (this);
			m_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule case-guard
		//

		public void _init ()
		{
			m_when = null;
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule case-guard

		// counter of all nodes associated with syntax rule case-guard
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule case-guard
		[DataMember (Name = "m_when")] public SyntaxTreeToken m_when { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule case-guard

		// delegate function (callback) prototype associated with syntax rule case-guard
		public delegate bool case_guard_Callback (SyntaxTreeCallbackReason reason, case_guard.production_kind kind, case_guard p_case_guard);

		// event associated with syntax rule case-guard
		public event case_guard_Callback case_guard_Event;

		// event trigger associated with syntax rule case-guard
		public bool Raise_case_guard_Event (SyntaxTreeCallbackReason reason, case_guard.production_kind kind, case_guard p_case_guard)
		{
			bool? status = case_guard_Event?.Invoke (reason, kind, p_case_guard);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule case-guard
		//
		// traverse syntax tree node associated with any production of syntax rule case-guard
		//

		public void Traverse (case_guard p_case_guard)
		{
			if (p_case_guard.isLocked())
				return;
			p_case_guard.dolock();
			case_guard.production_kind kind = (case_guard.production_kind) p_case_guard.kind;
			p_case_guard.turn_reset ();
			if (Raise_case_guard_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_case_guard))
			switch (kind)
			{
				case case_guard.production_kind.g_case_guard_1:
					// traverse syntax tree node associated with production
					// case-guard: when expression

					if (Raise_case_guard_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_case_guard))
						Traverse (p_case_guard.m_expression);
					p_case_guard.turn_inc ();
					Raise_case_guard_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_case_guard);
				break;
			}
			Raise_case_guard_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_case_guard);
			p_case_guard.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule case-guard
		//

		public void TraverseCommon (case_guard p_case_guard)
		{
			case_guard.production_kind kind = (case_guard.production_kind) p_case_guard.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_case_guard))
			switch (kind)
			{
				case case_guard.production_kind.g_case_guard_1:
					// traverse syntax tree node associated with production
					// case-guard: when expression

						TraverseCommon (p_case_guard.m_when);
						TraverseCommon (p_case_guard.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_case_guard);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule case-guard

		//
		// create syntax tree node associated with production
		// case-guard: when expression

		//

		public case_guard case_guard_1 (SyntaxTreeToken p_token, expression p_expression)
		{
			case_guard p_case_guard_ref = new case_guard(p_token, p_expression);
			p_token.parent = p_case_guard_ref;
			p_expression.parent = p_case_guard_ref;
			Raise_case_guard_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, case_guard.production_kind.g_case_guard_1, p_case_guard_ref);
			return p_case_guard_ref;
		}
		#endregion
	};
}
