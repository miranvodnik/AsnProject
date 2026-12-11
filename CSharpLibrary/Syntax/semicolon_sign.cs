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
	// class associated with syntax rule semicolon-sign
	//

	[DataContract]
	public class	semicolon_sign : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule semicolon-sign
		public enum production_kind : ushort	// enumerated production(s) of syntax rule semicolon-sign
		{
			g_semicolon_sign_1 = 1,	// ';'

		};
		#endregion
		#region production markers associated with the syntax rule semicolon-sign

		// markers associated with production: semicolon-sign -> ';'

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule semicolon-sign

		// Constructor declaration(s) associated with production(s) of syntax rule semicolon-sign

		//
		// Constructor associated with the following production(s)
		// semicolon-sign -> ';'

		//

		public semicolon_sign (SyntaxTreeToken p_token) : base ((uint) ProductionID._semicolon_sign_ID, (uint) production_kind.g_semicolon_sign_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_semicolon = p_token;
		}

		public semicolon_sign () { }

		// Copy constructor

		public semicolon_sign (semicolon_sign p_semicolon_sign) : base (p_semicolon_sign.id, p_semicolon_sign.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_semicolon_sign.appInfo;
			switch ((production_kind) p_semicolon_sign.kind)
			{
				case production_kind.g_semicolon_sign_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_semicolon = (p_semicolon_sign.m_semicolon != null) ? new SyntaxTreeToken (p_semicolon_sign.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "semicolon_sign" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new semicolon_sign (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule semicolon-sign

		// Content changing function(s) associated with production(s) of syntax rule semicolon-sign

		//
		// Content changing function associated with following production(s)
		// semicolon-sign -> ';'

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_semicolon_sign_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_semicolon = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule semicolon-sign
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule semicolon-sign

		//
		// emit production tree node associated with any production of syntax rule semicolon-sign
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_semicolon_sign_1:
					// emit syntax tree node associated with production
					// semicolon-sign: ';'

					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule semicolon-sign
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "semicolon_sign (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_semicolon_sign_1:
					// emit syntax tree node associated with production
					// semicolon-sign: ';'

					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule semicolon-sign

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule semicolon-sign with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			semicolon_sign.production_kind kind = (semicolon_sign.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case semicolon_sign.production_kind.g_semicolon_sign_1:
					// traverse syntax tree node associated with production
					// semicolon-sign: ';'

						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule semicolon-sign
		//

		public void _init ()
		{
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule semicolon-sign

		// counter of all nodes associated with syntax rule semicolon-sign
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule semicolon-sign
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule semicolon-sign

		// delegate function (callback) prototype associated with syntax rule semicolon-sign
		public delegate bool semicolon_sign_Callback (SyntaxTreeCallbackReason reason, semicolon_sign.production_kind kind, semicolon_sign p_semicolon_sign);

		// event associated with syntax rule semicolon-sign
		public event semicolon_sign_Callback semicolon_sign_Event;

		// event trigger associated with syntax rule semicolon-sign
		public bool Raise_semicolon_sign_Event (SyntaxTreeCallbackReason reason, semicolon_sign.production_kind kind, semicolon_sign p_semicolon_sign)
		{
			bool? status = semicolon_sign_Event?.Invoke (reason, kind, p_semicolon_sign);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule semicolon-sign
		//
		// traverse syntax tree node associated with any production of syntax rule semicolon-sign
		//

		public void Traverse (semicolon_sign p_semicolon_sign)
		{
			if (p_semicolon_sign.isLocked())
				return;
			p_semicolon_sign.dolock();
			semicolon_sign.production_kind kind = (semicolon_sign.production_kind) p_semicolon_sign.kind;
			p_semicolon_sign.turn_reset ();
			if (Raise_semicolon_sign_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_semicolon_sign))
			switch (kind)
			{
				case semicolon_sign.production_kind.g_semicolon_sign_1:
					// traverse syntax tree node associated with production
					// semicolon-sign: ';'

				break;
			}
			Raise_semicolon_sign_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_semicolon_sign);
			p_semicolon_sign.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule semicolon-sign
		//

		public void TraverseCommon (semicolon_sign p_semicolon_sign)
		{
			semicolon_sign.production_kind kind = (semicolon_sign.production_kind) p_semicolon_sign.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_semicolon_sign))
			switch (kind)
			{
				case semicolon_sign.production_kind.g_semicolon_sign_1:
					// traverse syntax tree node associated with production
					// semicolon-sign: ';'

						TraverseCommon (p_semicolon_sign.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_semicolon_sign);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule semicolon-sign

		//
		// create syntax tree node associated with production
		// semicolon-sign: ';'

		//

		public semicolon_sign semicolon_sign_1 (SyntaxTreeToken p_token)
		{
			semicolon_sign p_semicolon_sign_ref = new semicolon_sign(p_token);
			p_token.parent = p_semicolon_sign_ref;
			Raise_semicolon_sign_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, semicolon_sign.production_kind.g_semicolon_sign_1, p_semicolon_sign_ref);
			return p_semicolon_sign_ref;
		}
		#endregion
	};
}
