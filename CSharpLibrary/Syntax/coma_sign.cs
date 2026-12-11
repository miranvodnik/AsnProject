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
	// class associated with syntax rule coma-sign
	//

	[DataContract]
	public class	coma_sign : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule coma-sign
		public enum production_kind : ushort	// enumerated production(s) of syntax rule coma-sign
		{
			g_coma_sign_1 = 1,	// ','

		};
		#endregion
		#region production markers associated with the syntax rule coma-sign

		// markers associated with production: coma-sign -> ','

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule coma-sign

		// Constructor declaration(s) associated with production(s) of syntax rule coma-sign

		//
		// Constructor associated with the following production(s)
		// coma-sign -> ','

		//

		public coma_sign (SyntaxTreeToken p_token) : base ((uint) ProductionID._coma_sign_ID, (uint) production_kind.g_coma_sign_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_comma = p_token;
		}

		public coma_sign () { }

		// Copy constructor

		public coma_sign (coma_sign p_coma_sign) : base (p_coma_sign.id, p_coma_sign.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_coma_sign.appInfo;
			switch ((production_kind) p_coma_sign.kind)
			{
				case production_kind.g_coma_sign_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_comma = (p_coma_sign.m_comma != null) ? new SyntaxTreeToken (p_coma_sign.m_comma) : null) != null) m_comma.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "coma_sign" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new coma_sign (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_comma?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule coma-sign

		// Content changing function(s) associated with production(s) of syntax rule coma-sign

		//
		// Content changing function associated with following production(s)
		// coma-sign -> ','

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_coma_sign_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_comma = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule coma-sign
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_comma != null) && m_comma.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule coma-sign

		//
		// emit production tree node associated with any production of syntax rule coma-sign
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_coma_sign_1:
					// emit syntax tree node associated with production
					// coma-sign: ','

					s += m_comma.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule coma-sign
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "coma_sign (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_coma_sign_1:
					// emit syntax tree node associated with production
					// coma-sign: ','

					s += "comma";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule coma-sign

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule coma-sign with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			coma_sign.production_kind kind = (coma_sign.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case coma_sign.production_kind.g_coma_sign_1:
					// traverse syntax tree node associated with production
					// coma-sign: ','

						m_comma.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_comma?.reparent (this);
		}

		//
		// initialize object associated with syntax rule coma-sign
		//

		public void _init ()
		{
			m_comma = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule coma-sign

		// counter of all nodes associated with syntax rule coma-sign
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule coma-sign
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule coma-sign

		// delegate function (callback) prototype associated with syntax rule coma-sign
		public delegate bool coma_sign_Callback (SyntaxTreeCallbackReason reason, coma_sign.production_kind kind, coma_sign p_coma_sign);

		// event associated with syntax rule coma-sign
		public event coma_sign_Callback coma_sign_Event;

		// event trigger associated with syntax rule coma-sign
		public bool Raise_coma_sign_Event (SyntaxTreeCallbackReason reason, coma_sign.production_kind kind, coma_sign p_coma_sign)
		{
			bool? status = coma_sign_Event?.Invoke (reason, kind, p_coma_sign);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule coma-sign
		//
		// traverse syntax tree node associated with any production of syntax rule coma-sign
		//

		public void Traverse (coma_sign p_coma_sign)
		{
			if (p_coma_sign.isLocked())
				return;
			p_coma_sign.dolock();
			coma_sign.production_kind kind = (coma_sign.production_kind) p_coma_sign.kind;
			p_coma_sign.turn_reset ();
			if (Raise_coma_sign_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_coma_sign))
			switch (kind)
			{
				case coma_sign.production_kind.g_coma_sign_1:
					// traverse syntax tree node associated with production
					// coma-sign: ','

				break;
			}
			Raise_coma_sign_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_coma_sign);
			p_coma_sign.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule coma-sign
		//

		public void TraverseCommon (coma_sign p_coma_sign)
		{
			coma_sign.production_kind kind = (coma_sign.production_kind) p_coma_sign.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_coma_sign))
			switch (kind)
			{
				case coma_sign.production_kind.g_coma_sign_1:
					// traverse syntax tree node associated with production
					// coma-sign: ','

						TraverseCommon (p_coma_sign.m_comma);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_coma_sign);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule coma-sign

		//
		// create syntax tree node associated with production
		// coma-sign: ','

		//

		public coma_sign coma_sign_1 (SyntaxTreeToken p_token)
		{
			coma_sign p_coma_sign_ref = new coma_sign(p_token);
			p_token.parent = p_coma_sign_ref;
			Raise_coma_sign_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, coma_sign.production_kind.g_coma_sign_1, p_coma_sign_ref);
			return p_coma_sign_ref;
		}
		#endregion
	};
}
