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
	// class associated with syntax rule right-shift
	//

	[DataContract]
	public class	right_shift : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule right-shift
		public enum production_kind : ushort	// enumerated production(s) of syntax rule right-shift
		{
			g_right_shift_1 = 1,	// '>' '>'

		};
		#endregion
		#region production markers associated with the syntax rule right-shift

		// markers associated with production: right-shift -> '>' '>'

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule right-shift

		// Constructor declaration(s) associated with production(s) of syntax rule right-shift

		//
		// Constructor associated with the following production(s)
		// right-shift -> '>' '>'

		//

		public right_shift (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._right_shift_ID, (uint) production_kind.g_right_shift_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_gt_op = p_token;
			children[1] = m_gt_op_1 = p_token_1;
		}

		public right_shift () { }

		// Copy constructor

		public right_shift (right_shift p_right_shift) : base (p_right_shift.id, p_right_shift.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_right_shift.appInfo;
			switch ((production_kind) p_right_shift.kind)
			{
				case production_kind.g_right_shift_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_gt_op = (p_right_shift.m_gt_op != null) ? new SyntaxTreeToken (p_right_shift.m_gt_op) : null) != null) m_gt_op.parent = this;
					if ((children [1] = m_gt_op_1 = (p_right_shift.m_gt_op_1 != null) ? new SyntaxTreeToken (p_right_shift.m_gt_op_1) : null) != null) m_gt_op_1.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "right_shift" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new right_shift (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_gt_op?.Dispose ();
			m_gt_op_1?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule right-shift

		// Content changing function(s) associated with production(s) of syntax rule right-shift

		//
		// Content changing function associated with following production(s)
		// right-shift -> '>' '>'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_right_shift_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_gt_op = p_token;
			children [1] = m_gt_op_1 = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule right-shift
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_gt_op != null) && m_gt_op.checkInclusion (element) ||
				(m_gt_op_1 != null) && m_gt_op_1.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule right-shift

		//
		// emit production tree node associated with any production of syntax rule right-shift
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_right_shift_1:
					// emit syntax tree node associated with production
					// right-shift: '>' '>'

					s += m_gt_op.Emit (depth - 1);
					s += " ";
					s += m_gt_op_1.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule right-shift
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "right_shift (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_right_shift_1:
					// emit syntax tree node associated with production
					// right-shift: '>' '>'

					s += "gt_op";
					s += ' ';
					s += "gt_op";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule right-shift

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule right-shift with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			right_shift.production_kind kind = (right_shift.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case right_shift.production_kind.g_right_shift_1:
					// traverse syntax tree node associated with production
					// right-shift: '>' '>'

						m_gt_op.Visit (visitor, appData);
						m_gt_op_1.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_gt_op?.reparent (this);
			m_gt_op_1?.reparent (this);

		}

		//
		// initialize object associated with syntax rule right-shift
		//

		public void _init ()
		{
			m_gt_op = null;
			m_gt_op_1 = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule right-shift

		// counter of all nodes associated with syntax rule right-shift
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule right-shift
		[DataMember (Name = "m_gt_op")] public SyntaxTreeToken m_gt_op { get; private set; }
		[DataMember (Name = "m_gt_op_1")] public SyntaxTreeToken m_gt_op_1 { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule right-shift

		// delegate function (callback) prototype associated with syntax rule right-shift
		public delegate bool right_shift_Callback (SyntaxTreeCallbackReason reason, right_shift.production_kind kind, right_shift p_right_shift);

		// event associated with syntax rule right-shift
		public event right_shift_Callback right_shift_Event;

		// event trigger associated with syntax rule right-shift
		public bool Raise_right_shift_Event (SyntaxTreeCallbackReason reason, right_shift.production_kind kind, right_shift p_right_shift)
		{
			bool? status = right_shift_Event?.Invoke (reason, kind, p_right_shift);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule right-shift
		//
		// traverse syntax tree node associated with any production of syntax rule right-shift
		//

		public void Traverse (right_shift p_right_shift)
		{
			if (p_right_shift.isLocked())
				return;
			p_right_shift.dolock();
			right_shift.production_kind kind = (right_shift.production_kind) p_right_shift.kind;
			p_right_shift.turn_reset ();
			if (Raise_right_shift_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_right_shift))
			switch (kind)
			{
				case right_shift.production_kind.g_right_shift_1:
					// traverse syntax tree node associated with production
					// right-shift: '>' '>'

				break;
			}
			Raise_right_shift_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_right_shift);
			p_right_shift.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule right-shift
		//

		public void TraverseCommon (right_shift p_right_shift)
		{
			right_shift.production_kind kind = (right_shift.production_kind) p_right_shift.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_right_shift))
			switch (kind)
			{
				case right_shift.production_kind.g_right_shift_1:
					// traverse syntax tree node associated with production
					// right-shift: '>' '>'

						TraverseCommon (p_right_shift.m_gt_op);
						TraverseCommon (p_right_shift.m_gt_op_1);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_right_shift);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule right-shift

		//
		// create syntax tree node associated with production
		// right-shift: '>' '>'

		//

		public right_shift right_shift_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			right_shift p_right_shift_ref = new right_shift(p_token, p_token_1);
			p_token.parent = p_right_shift_ref;
			p_token_1.parent = p_right_shift_ref;
			Raise_right_shift_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, right_shift.production_kind.g_right_shift_1, p_right_shift_ref);
			return p_right_shift_ref;
		}
		#endregion
	};
}
