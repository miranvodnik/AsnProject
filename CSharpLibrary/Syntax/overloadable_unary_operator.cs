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
	// class associated with syntax rule overloadable-unary-operator
	//

	[DataContract]
	public class	overloadable_unary_operator : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule overloadable-unary-operator
		public enum production_kind : ushort	// enumerated production(s) of syntax rule overloadable-unary-operator
		{
			g_overloadable_unary_operator_1 = 1,	// '+'

			g_overloadable_unary_operator_2 = 2,	// '-'

			g_overloadable_unary_operator_3 = 3,	// '!'

			g_overloadable_unary_operator_4 = 4,	// '~'

			g_overloadable_unary_operator_5 = 5,	// '++'

			g_overloadable_unary_operator_6 = 6,	// '--'

			g_overloadable_unary_operator_7 = 7,	// true

			g_overloadable_unary_operator_8 = 8,	// false

		};
		#endregion
		#region production markers associated with the syntax rule overloadable-unary-operator

		// markers associated with production: overloadable-unary-operator -> '+'

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: overloadable-unary-operator -> '-'

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: overloadable-unary-operator -> '!'

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: overloadable-unary-operator -> '~'

		public enum production_marker_4 : ushort
		{
			final
		};

		// markers associated with production: overloadable-unary-operator -> '++'

		public enum production_marker_5 : ushort
		{
			final
		};

		// markers associated with production: overloadable-unary-operator -> '--'

		public enum production_marker_6 : ushort
		{
			final
		};

		// markers associated with production: overloadable-unary-operator -> true

		public enum production_marker_7 : ushort
		{
			final
		};

		// markers associated with production: overloadable-unary-operator -> false

		public enum production_marker_8 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule overloadable-unary-operator

		// Constructor declaration(s) associated with production(s) of syntax rule overloadable-unary-operator

		//
		// Constructor associated with the following production(s)
		// overloadable-unary-operator -> '+'

		// overloadable-unary-operator -> '-'

		// overloadable-unary-operator -> '!'

		// overloadable-unary-operator -> '~'

		// overloadable-unary-operator -> '++'

		// overloadable-unary-operator -> '--'

		// overloadable-unary-operator -> true

		// overloadable-unary-operator -> false

		//

		public overloadable_unary_operator (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._overloadable_unary_operator_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_overloadable_unary_operator_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_add_op = p_token;
				break;
			case production_kind.g_overloadable_unary_operator_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_sub_op = p_token;
				break;
			case production_kind.g_overloadable_unary_operator_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_not_op = p_token;
				break;
			case production_kind.g_overloadable_unary_operator_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_inv_op = p_token;
				break;
			case production_kind.g_overloadable_unary_operator_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_uinc_op = p_token;
				break;
			case production_kind.g_overloadable_unary_operator_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_udec_op = p_token;
				break;
			case production_kind.g_overloadable_unary_operator_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_true = p_token;
				break;
			case production_kind.g_overloadable_unary_operator_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_false = p_token;
				break;
			default:
				{
					string[] args = new string[] { "overloadable_unary_operator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public overloadable_unary_operator () { }

		// Copy constructor

		public overloadable_unary_operator (overloadable_unary_operator p_overloadable_unary_operator) : base (p_overloadable_unary_operator.id, p_overloadable_unary_operator.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_overloadable_unary_operator.appInfo;
			switch ((production_kind) p_overloadable_unary_operator.kind)
			{
				case production_kind.g_overloadable_unary_operator_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_add_op = (p_overloadable_unary_operator.m_add_op != null) ? new SyntaxTreeToken (p_overloadable_unary_operator.m_add_op) : null) != null) m_add_op.parent = this;
					break;
				case production_kind.g_overloadable_unary_operator_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_sub_op = (p_overloadable_unary_operator.m_sub_op != null) ? new SyntaxTreeToken (p_overloadable_unary_operator.m_sub_op) : null) != null) m_sub_op.parent = this;
					break;
				case production_kind.g_overloadable_unary_operator_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_not_op = (p_overloadable_unary_operator.m_not_op != null) ? new SyntaxTreeToken (p_overloadable_unary_operator.m_not_op) : null) != null) m_not_op.parent = this;
					break;
				case production_kind.g_overloadable_unary_operator_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_inv_op = (p_overloadable_unary_operator.m_inv_op != null) ? new SyntaxTreeToken (p_overloadable_unary_operator.m_inv_op) : null) != null) m_inv_op.parent = this;
					break;
				case production_kind.g_overloadable_unary_operator_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_uinc_op = (p_overloadable_unary_operator.m_uinc_op != null) ? new SyntaxTreeToken (p_overloadable_unary_operator.m_uinc_op) : null) != null) m_uinc_op.parent = this;
					break;
				case production_kind.g_overloadable_unary_operator_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_udec_op = (p_overloadable_unary_operator.m_udec_op != null) ? new SyntaxTreeToken (p_overloadable_unary_operator.m_udec_op) : null) != null) m_udec_op.parent = this;
					break;
				case production_kind.g_overloadable_unary_operator_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_true = (p_overloadable_unary_operator.m_true != null) ? new SyntaxTreeToken (p_overloadable_unary_operator.m_true) : null) != null) m_true.parent = this;
					break;
				case production_kind.g_overloadable_unary_operator_8:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_false = (p_overloadable_unary_operator.m_false != null) ? new SyntaxTreeToken (p_overloadable_unary_operator.m_false) : null) != null) m_false.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "overloadable_unary_operator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new overloadable_unary_operator (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_add_op?.Dispose ();
			m_sub_op?.Dispose ();
			m_not_op?.Dispose ();
			m_inv_op?.Dispose ();
			m_uinc_op?.Dispose ();
			m_udec_op?.Dispose ();
			m_true?.Dispose ();
			m_false?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule overloadable-unary-operator

		// Content changing function(s) associated with production(s) of syntax rule overloadable-unary-operator

		//
		// Content changing function associated with following production(s)
		// overloadable-unary-operator -> '+'

		// overloadable-unary-operator -> '-'

		// overloadable-unary-operator -> '!'

		// overloadable-unary-operator -> '~'

		// overloadable-unary-operator -> '++'

		// overloadable-unary-operator -> '--'

		// overloadable-unary-operator -> true

		// overloadable-unary-operator -> false

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_overloadable_unary_operator_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_add_op = p_token;
				break;
			case production_kind.g_overloadable_unary_operator_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_sub_op = p_token;
				break;
			case production_kind.g_overloadable_unary_operator_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_not_op = p_token;
				break;
			case production_kind.g_overloadable_unary_operator_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_inv_op = p_token;
				break;
			case production_kind.g_overloadable_unary_operator_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_uinc_op = p_token;
				break;
			case production_kind.g_overloadable_unary_operator_6:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_udec_op = p_token;
				break;
			case production_kind.g_overloadable_unary_operator_7:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_true = p_token;
				break;
			case production_kind.g_overloadable_unary_operator_8:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_false = p_token;
				break;
			default:
				{
					string[] args = new string[] { "overloadable_unary_operator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule overloadable-unary-operator
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_add_op != null) && m_add_op.checkInclusion (element) ||
				(m_sub_op != null) && m_sub_op.checkInclusion (element) ||
				(m_not_op != null) && m_not_op.checkInclusion (element) ||
				(m_inv_op != null) && m_inv_op.checkInclusion (element) ||
				(m_uinc_op != null) && m_uinc_op.checkInclusion (element) ||
				(m_udec_op != null) && m_udec_op.checkInclusion (element) ||
				(m_true != null) && m_true.checkInclusion (element) ||
				(m_false != null) && m_false.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule overloadable-unary-operator

		//
		// emit production tree node associated with any production of syntax rule overloadable-unary-operator
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_overloadable_unary_operator_1:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: '+'

					s += m_add_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_unary_operator_2:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: '-'

					s += m_sub_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_unary_operator_3:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: '!'

					s += m_not_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_unary_operator_4:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: '~'

					s += m_inv_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_unary_operator_5:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: '++'

					s += m_uinc_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_unary_operator_6:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: '--'

					s += m_udec_op.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_unary_operator_7:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: true

					s += m_true.Emit (depth - 1);
				break;
				case production_kind.g_overloadable_unary_operator_8:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: false

					s += m_false.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule overloadable-unary-operator
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "overloadable_unary_operator (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_overloadable_unary_operator_1:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: '+'

					s += "add_op";
				break;
				case production_kind.g_overloadable_unary_operator_2:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: '-'

					s += "sub_op";
				break;
				case production_kind.g_overloadable_unary_operator_3:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: '!'

					s += "not_op";
				break;
				case production_kind.g_overloadable_unary_operator_4:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: '~'

					s += "inv_op";
				break;
				case production_kind.g_overloadable_unary_operator_5:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: '++'

					s += "uinc_op";
				break;
				case production_kind.g_overloadable_unary_operator_6:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: '--'

					s += "udec_op";
				break;
				case production_kind.g_overloadable_unary_operator_7:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: true

					s += "true";
				break;
				case production_kind.g_overloadable_unary_operator_8:
					// emit syntax tree node associated with production
					// overloadable-unary-operator: false

					s += "false";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule overloadable-unary-operator

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule overloadable-unary-operator with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			overloadable_unary_operator.production_kind kind = (overloadable_unary_operator.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_1:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '+'

						m_add_op.Visit (visitor, appData);
				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_2:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '-'

						m_sub_op.Visit (visitor, appData);
				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_3:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '!'

						m_not_op.Visit (visitor, appData);
				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_4:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '~'

						m_inv_op.Visit (visitor, appData);
				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_5:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '++'

						m_uinc_op.Visit (visitor, appData);
				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_6:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '--'

						m_udec_op.Visit (visitor, appData);
				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_7:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: true

						m_true.Visit (visitor, appData);
				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_8:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: false

						m_false.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_add_op?.reparent (this);
			m_sub_op?.reparent (this);
			m_not_op?.reparent (this);
			m_inv_op?.reparent (this);
			m_uinc_op?.reparent (this);
			m_udec_op?.reparent (this);
			m_true?.reparent (this);
			m_false?.reparent (this);
		}

		//
		// initialize object associated with syntax rule overloadable-unary-operator
		//

		public void _init ()
		{
			m_add_op = null;
			m_sub_op = null;
			m_not_op = null;
			m_inv_op = null;
			m_uinc_op = null;
			m_udec_op = null;
			m_true = null;
			m_false = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule overloadable-unary-operator

		// counter of all nodes associated with syntax rule overloadable-unary-operator
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule overloadable-unary-operator
		[DataMember (Name = "m_add_op")] public SyntaxTreeToken m_add_op { get; private set; }
		[DataMember (Name = "m_sub_op")] public SyntaxTreeToken m_sub_op { get; private set; }
		[DataMember (Name = "m_not_op")] public SyntaxTreeToken m_not_op { get; private set; }
		[DataMember (Name = "m_inv_op")] public SyntaxTreeToken m_inv_op { get; private set; }
		[DataMember (Name = "m_uinc_op")] public SyntaxTreeToken m_uinc_op { get; private set; }
		[DataMember (Name = "m_udec_op")] public SyntaxTreeToken m_udec_op { get; private set; }
		[DataMember (Name = "m_true")] public SyntaxTreeToken m_true { get; private set; }
		[DataMember (Name = "m_false")] public SyntaxTreeToken m_false { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule overloadable-unary-operator

		// delegate function (callback) prototype associated with syntax rule overloadable-unary-operator
		public delegate bool overloadable_unary_operator_Callback (SyntaxTreeCallbackReason reason, overloadable_unary_operator.production_kind kind, overloadable_unary_operator p_overloadable_unary_operator);

		// event associated with syntax rule overloadable-unary-operator
		public event overloadable_unary_operator_Callback overloadable_unary_operator_Event;

		// event trigger associated with syntax rule overloadable-unary-operator
		public bool Raise_overloadable_unary_operator_Event (SyntaxTreeCallbackReason reason, overloadable_unary_operator.production_kind kind, overloadable_unary_operator p_overloadable_unary_operator)
		{
			bool? status = overloadable_unary_operator_Event?.Invoke (reason, kind, p_overloadable_unary_operator);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule overloadable-unary-operator
		//
		// traverse syntax tree node associated with any production of syntax rule overloadable-unary-operator
		//

		public void Traverse (overloadable_unary_operator p_overloadable_unary_operator)
		{
			if (p_overloadable_unary_operator.isLocked())
				return;
			p_overloadable_unary_operator.dolock();
			overloadable_unary_operator.production_kind kind = (overloadable_unary_operator.production_kind) p_overloadable_unary_operator.kind;
			p_overloadable_unary_operator.turn_reset ();
			if (Raise_overloadable_unary_operator_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_overloadable_unary_operator))
			switch (kind)
			{
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_1:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '+'

				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_2:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '-'

				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_3:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '!'

				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_4:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '~'

				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_5:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '++'

				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_6:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '--'

				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_7:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: true

				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_8:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: false

				break;
			}
			Raise_overloadable_unary_operator_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_overloadable_unary_operator);
			p_overloadable_unary_operator.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule overloadable-unary-operator
		//

		public void TraverseCommon (overloadable_unary_operator p_overloadable_unary_operator)
		{
			overloadable_unary_operator.production_kind kind = (overloadable_unary_operator.production_kind) p_overloadable_unary_operator.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_overloadable_unary_operator))
			switch (kind)
			{
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_1:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '+'

						TraverseCommon (p_overloadable_unary_operator.m_add_op);
				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_2:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '-'

						TraverseCommon (p_overloadable_unary_operator.m_sub_op);
				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_3:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '!'

						TraverseCommon (p_overloadable_unary_operator.m_not_op);
				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_4:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '~'

						TraverseCommon (p_overloadable_unary_operator.m_inv_op);
				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_5:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '++'

						TraverseCommon (p_overloadable_unary_operator.m_uinc_op);
				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_6:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: '--'

						TraverseCommon (p_overloadable_unary_operator.m_udec_op);
				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_7:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: true

						TraverseCommon (p_overloadable_unary_operator.m_true);
				break;
				case overloadable_unary_operator.production_kind.g_overloadable_unary_operator_8:
					// traverse syntax tree node associated with production
					// overloadable-unary-operator: false

						TraverseCommon (p_overloadable_unary_operator.m_false);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_overloadable_unary_operator);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule overloadable-unary-operator

		//
		// create syntax tree node associated with production
		// overloadable-unary-operator: '+'

		//

		public overloadable_unary_operator overloadable_unary_operator_1 (SyntaxTreeToken p_token)
		{
			overloadable_unary_operator p_overloadable_unary_operator_ref = new overloadable_unary_operator(p_token, 1);
			p_token.parent = p_overloadable_unary_operator_ref;
			Raise_overloadable_unary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_unary_operator.production_kind.g_overloadable_unary_operator_1, p_overloadable_unary_operator_ref);
			return p_overloadable_unary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-unary-operator: '-'

		//

		public overloadable_unary_operator overloadable_unary_operator_2 (SyntaxTreeToken p_token)
		{
			overloadable_unary_operator p_overloadable_unary_operator_ref = new overloadable_unary_operator(p_token, 2);
			p_token.parent = p_overloadable_unary_operator_ref;
			Raise_overloadable_unary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_unary_operator.production_kind.g_overloadable_unary_operator_2, p_overloadable_unary_operator_ref);
			return p_overloadable_unary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-unary-operator: '!'

		//

		public overloadable_unary_operator overloadable_unary_operator_3 (SyntaxTreeToken p_token)
		{
			overloadable_unary_operator p_overloadable_unary_operator_ref = new overloadable_unary_operator(p_token, 3);
			p_token.parent = p_overloadable_unary_operator_ref;
			Raise_overloadable_unary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_unary_operator.production_kind.g_overloadable_unary_operator_3, p_overloadable_unary_operator_ref);
			return p_overloadable_unary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-unary-operator: '~'

		//

		public overloadable_unary_operator overloadable_unary_operator_4 (SyntaxTreeToken p_token)
		{
			overloadable_unary_operator p_overloadable_unary_operator_ref = new overloadable_unary_operator(p_token, 4);
			p_token.parent = p_overloadable_unary_operator_ref;
			Raise_overloadable_unary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_unary_operator.production_kind.g_overloadable_unary_operator_4, p_overloadable_unary_operator_ref);
			return p_overloadable_unary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-unary-operator: '++'

		//

		public overloadable_unary_operator overloadable_unary_operator_5 (SyntaxTreeToken p_token)
		{
			overloadable_unary_operator p_overloadable_unary_operator_ref = new overloadable_unary_operator(p_token, 5);
			p_token.parent = p_overloadable_unary_operator_ref;
			Raise_overloadable_unary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_unary_operator.production_kind.g_overloadable_unary_operator_5, p_overloadable_unary_operator_ref);
			return p_overloadable_unary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-unary-operator: '--'

		//

		public overloadable_unary_operator overloadable_unary_operator_6 (SyntaxTreeToken p_token)
		{
			overloadable_unary_operator p_overloadable_unary_operator_ref = new overloadable_unary_operator(p_token, 6);
			p_token.parent = p_overloadable_unary_operator_ref;
			Raise_overloadable_unary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_unary_operator.production_kind.g_overloadable_unary_operator_6, p_overloadable_unary_operator_ref);
			return p_overloadable_unary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-unary-operator: true

		//

		public overloadable_unary_operator overloadable_unary_operator_7 (SyntaxTreeToken p_token)
		{
			overloadable_unary_operator p_overloadable_unary_operator_ref = new overloadable_unary_operator(p_token, 7);
			p_token.parent = p_overloadable_unary_operator_ref;
			Raise_overloadable_unary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_unary_operator.production_kind.g_overloadable_unary_operator_7, p_overloadable_unary_operator_ref);
			return p_overloadable_unary_operator_ref;
		}

		//
		// create syntax tree node associated with production
		// overloadable-unary-operator: false

		//

		public overloadable_unary_operator overloadable_unary_operator_8 (SyntaxTreeToken p_token)
		{
			overloadable_unary_operator p_overloadable_unary_operator_ref = new overloadable_unary_operator(p_token, 8);
			p_token.parent = p_overloadable_unary_operator_ref;
			Raise_overloadable_unary_operator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, overloadable_unary_operator.production_kind.g_overloadable_unary_operator_8, p_overloadable_unary_operator_ref);
			return p_overloadable_unary_operator_ref;
		}
		#endregion
	};
}
