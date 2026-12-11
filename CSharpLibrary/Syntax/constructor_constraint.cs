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
	// class associated with syntax rule constructor-constraint
	//

	[DataContract]
	public class	constructor_constraint : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule constructor-constraint
		public enum production_kind : ushort	// enumerated production(s) of syntax rule constructor-constraint
		{
			g_constructor_constraint_1 = 1,	// new '(' ')'

		};
		#endregion
		#region production markers associated with the syntax rule constructor-constraint

		// markers associated with production: constructor-constraint -> new '(' ')'

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule constructor-constraint

		// Constructor declaration(s) associated with production(s) of syntax rule constructor-constraint

		//
		// Constructor associated with the following production(s)
		// constructor-constraint -> new '(' ')'

		//

		public constructor_constraint (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._constructor_constraint_ID, (uint) production_kind.g_constructor_constraint_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_new = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_rrb = p_token_2;
		}

		public constructor_constraint () { }

		// Copy constructor

		public constructor_constraint (constructor_constraint p_constructor_constraint) : base (p_constructor_constraint.id, p_constructor_constraint.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_constructor_constraint.appInfo;
			switch ((production_kind) p_constructor_constraint.kind)
			{
				case production_kind.g_constructor_constraint_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_new = (p_constructor_constraint.m_new != null) ? new SyntaxTreeToken (p_constructor_constraint.m_new) : null) != null) m_new.parent = this;
					if ((children [1] = m_lrb = (p_constructor_constraint.m_lrb != null) ? new SyntaxTreeToken (p_constructor_constraint.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_rrb = (p_constructor_constraint.m_rrb != null) ? new SyntaxTreeToken (p_constructor_constraint.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "constructor_constraint" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new constructor_constraint (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_new?.Dispose ();
			m_lrb?.Dispose ();
			m_rrb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule constructor-constraint

		// Content changing function(s) associated with production(s) of syntax rule constructor-constraint

		//
		// Content changing function associated with following production(s)
		// constructor-constraint -> new '(' ')'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_constructor_constraint_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_new = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_rrb = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule constructor-constraint
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_new != null) && m_new.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule constructor-constraint

		//
		// emit production tree node associated with any production of syntax rule constructor-constraint
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_constructor_constraint_1:
					// emit syntax tree node associated with production
					// constructor-constraint: new '(' ')'

					s += m_new.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule constructor-constraint
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "constructor_constraint (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_constructor_constraint_1:
					// emit syntax tree node associated with production
					// constructor-constraint: new '(' ')'

					s += "new";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule constructor-constraint

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-constraint with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			constructor_constraint.production_kind kind = (constructor_constraint.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case constructor_constraint.production_kind.g_constructor_constraint_1:
					// traverse syntax tree node associated with production
					// constructor-constraint: new '(' ')'

						m_new.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_new?.reparent (this);
			m_lrb?.reparent (this);
			m_rrb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule constructor-constraint
		//

		public void _init ()
		{
			m_new = null;
			m_lrb = null;
			m_rrb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule constructor-constraint

		// counter of all nodes associated with syntax rule constructor-constraint
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule constructor-constraint
		[DataMember (Name = "m_new")] public SyntaxTreeToken m_new { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule constructor-constraint

		// delegate function (callback) prototype associated with syntax rule constructor-constraint
		public delegate bool constructor_constraint_Callback (SyntaxTreeCallbackReason reason, constructor_constraint.production_kind kind, constructor_constraint p_constructor_constraint);

		// event associated with syntax rule constructor-constraint
		public event constructor_constraint_Callback constructor_constraint_Event;

		// event trigger associated with syntax rule constructor-constraint
		public bool Raise_constructor_constraint_Event (SyntaxTreeCallbackReason reason, constructor_constraint.production_kind kind, constructor_constraint p_constructor_constraint)
		{
			bool? status = constructor_constraint_Event?.Invoke (reason, kind, p_constructor_constraint);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule constructor-constraint
		//
		// traverse syntax tree node associated with any production of syntax rule constructor-constraint
		//

		public void Traverse (constructor_constraint p_constructor_constraint)
		{
			if (p_constructor_constraint.isLocked())
				return;
			p_constructor_constraint.dolock();
			constructor_constraint.production_kind kind = (constructor_constraint.production_kind) p_constructor_constraint.kind;
			p_constructor_constraint.turn_reset ();
			if (Raise_constructor_constraint_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_constructor_constraint))
			switch (kind)
			{
				case constructor_constraint.production_kind.g_constructor_constraint_1:
					// traverse syntax tree node associated with production
					// constructor-constraint: new '(' ')'

				break;
			}
			Raise_constructor_constraint_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_constructor_constraint);
			p_constructor_constraint.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-constraint
		//

		public void TraverseCommon (constructor_constraint p_constructor_constraint)
		{
			constructor_constraint.production_kind kind = (constructor_constraint.production_kind) p_constructor_constraint.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_constructor_constraint))
			switch (kind)
			{
				case constructor_constraint.production_kind.g_constructor_constraint_1:
					// traverse syntax tree node associated with production
					// constructor-constraint: new '(' ')'

						TraverseCommon (p_constructor_constraint.m_new);
						TraverseCommon (p_constructor_constraint.m_lrb);
						TraverseCommon (p_constructor_constraint.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_constructor_constraint);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule constructor-constraint

		//
		// create syntax tree node associated with production
		// constructor-constraint: new '(' ')'

		//

		public constructor_constraint constructor_constraint_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2)
		{
			constructor_constraint p_constructor_constraint_ref = new constructor_constraint(p_token, p_token_1, p_token_2);
			p_token.parent = p_constructor_constraint_ref;
			p_token_1.parent = p_constructor_constraint_ref;
			p_token_2.parent = p_constructor_constraint_ref;
			Raise_constructor_constraint_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_constraint.production_kind.g_constructor_constraint_1, p_constructor_constraint_ref);
			return p_constructor_constraint_ref;
		}
		#endregion
	};
}
