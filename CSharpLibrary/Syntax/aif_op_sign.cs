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
	// class associated with syntax rule aif-op-sign
	//

	[DataContract]
	public class	aif_op_sign : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule aif-op-sign
		public enum production_kind : ushort	// enumerated production(s) of syntax rule aif-op-sign
		{
			g_aif_op_sign_1 = 1,	// '?'

		};
		#endregion
		#region production markers associated with the syntax rule aif-op-sign

		// markers associated with production: aif-op-sign -> '?'

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule aif-op-sign

		// Constructor declaration(s) associated with production(s) of syntax rule aif-op-sign

		//
		// Constructor associated with the following production(s)
		// aif-op-sign -> '?'

		//

		public aif_op_sign (SyntaxTreeToken p_token) : base ((uint) ProductionID._aif_op_sign_ID, (uint) production_kind.g_aif_op_sign_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_aif_op = p_token;
		}

		public aif_op_sign () { }

		// Copy constructor

		public aif_op_sign (aif_op_sign p_aif_op_sign) : base (p_aif_op_sign.id, p_aif_op_sign.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_aif_op_sign.appInfo;
			switch ((production_kind) p_aif_op_sign.kind)
			{
				case production_kind.g_aif_op_sign_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_aif_op = (p_aif_op_sign.m_aif_op != null) ? new SyntaxTreeToken (p_aif_op_sign.m_aif_op) : null) != null) m_aif_op.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "aif_op_sign" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new aif_op_sign (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_aif_op?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule aif-op-sign

		// Content changing function(s) associated with production(s) of syntax rule aif-op-sign

		//
		// Content changing function associated with following production(s)
		// aif-op-sign -> '?'

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_aif_op_sign_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_aif_op = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule aif-op-sign
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_aif_op != null) && m_aif_op.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule aif-op-sign

		//
		// emit production tree node associated with any production of syntax rule aif-op-sign
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_aif_op_sign_1:
					// emit syntax tree node associated with production
					// aif-op-sign: '?'

					s += m_aif_op.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule aif-op-sign
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "aif_op_sign (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_aif_op_sign_1:
					// emit syntax tree node associated with production
					// aif-op-sign: '?'

					s += "aif_op";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule aif-op-sign

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule aif-op-sign with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			aif_op_sign.production_kind kind = (aif_op_sign.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case aif_op_sign.production_kind.g_aif_op_sign_1:
					// traverse syntax tree node associated with production
					// aif-op-sign: '?'

						m_aif_op.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_aif_op?.reparent (this);
		}

		//
		// initialize object associated with syntax rule aif-op-sign
		//

		public void _init ()
		{
			m_aif_op = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule aif-op-sign

		// counter of all nodes associated with syntax rule aif-op-sign
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule aif-op-sign
		[DataMember (Name = "m_aif_op")] public SyntaxTreeToken m_aif_op { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule aif-op-sign

		// delegate function (callback) prototype associated with syntax rule aif-op-sign
		public delegate bool aif_op_sign_Callback (SyntaxTreeCallbackReason reason, aif_op_sign.production_kind kind, aif_op_sign p_aif_op_sign);

		// event associated with syntax rule aif-op-sign
		public event aif_op_sign_Callback aif_op_sign_Event;

		// event trigger associated with syntax rule aif-op-sign
		public bool Raise_aif_op_sign_Event (SyntaxTreeCallbackReason reason, aif_op_sign.production_kind kind, aif_op_sign p_aif_op_sign)
		{
			bool? status = aif_op_sign_Event?.Invoke (reason, kind, p_aif_op_sign);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule aif-op-sign
		//
		// traverse syntax tree node associated with any production of syntax rule aif-op-sign
		//

		public void Traverse (aif_op_sign p_aif_op_sign)
		{
			if (p_aif_op_sign.isLocked())
				return;
			p_aif_op_sign.dolock();
			aif_op_sign.production_kind kind = (aif_op_sign.production_kind) p_aif_op_sign.kind;
			p_aif_op_sign.turn_reset ();
			if (Raise_aif_op_sign_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_aif_op_sign))
			switch (kind)
			{
				case aif_op_sign.production_kind.g_aif_op_sign_1:
					// traverse syntax tree node associated with production
					// aif-op-sign: '?'

				break;
			}
			Raise_aif_op_sign_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_aif_op_sign);
			p_aif_op_sign.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule aif-op-sign
		//

		public void TraverseCommon (aif_op_sign p_aif_op_sign)
		{
			aif_op_sign.production_kind kind = (aif_op_sign.production_kind) p_aif_op_sign.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_aif_op_sign))
			switch (kind)
			{
				case aif_op_sign.production_kind.g_aif_op_sign_1:
					// traverse syntax tree node associated with production
					// aif-op-sign: '?'

						TraverseCommon (p_aif_op_sign.m_aif_op);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_aif_op_sign);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule aif-op-sign

		//
		// create syntax tree node associated with production
		// aif-op-sign: '?'

		//

		public aif_op_sign aif_op_sign_1 (SyntaxTreeToken p_token)
		{
			aif_op_sign p_aif_op_sign_ref = new aif_op_sign(p_token);
			p_token.parent = p_aif_op_sign_ref;
			Raise_aif_op_sign_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, aif_op_sign.production_kind.g_aif_op_sign_1, p_aif_op_sign_ref);
			return p_aif_op_sign_ref;
		}
		#endregion
	};
}
