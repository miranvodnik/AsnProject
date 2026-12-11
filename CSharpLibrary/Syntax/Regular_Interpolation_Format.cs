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
	// class associated with syntax rule Regular-Interpolation-Format
	//

	[DataContract]
	public class	Regular_Interpolation_Format : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule Regular-Interpolation-Format
		public enum production_kind : ushort	// enumerated production(s) of syntax rule Regular-Interpolation-Format
		{
			g_Regular_Interpolation_Format_1 = 1,	// ':' Regular-Interpolation-Format-body

		};
		#endregion
		#region production markers associated with the syntax rule Regular-Interpolation-Format

		// markers associated with production: Regular-Interpolation-Format -> ':' Regular-Interpolation-Format-body

		public enum production_marker_1 : ushort
		{
			m_Regular_Interpolation_Format_body,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule Regular-Interpolation-Format

		// Constructor declaration(s) associated with production(s) of syntax rule Regular-Interpolation-Format

		//
		// Constructor associated with the following production(s)
		// Regular-Interpolation-Format -> ':' Regular-Interpolation-Format-body

		//

		public Regular_Interpolation_Format (SyntaxTreeToken p_token, Regular_Interpolation_Format_body p_Regular_Interpolation_Format_body) : base ((uint) ProductionID._Regular_Interpolation_Format_ID, (uint) production_kind.g_Regular_Interpolation_Format_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_colon = p_token;
			children[1] = m_Regular_Interpolation_Format_body = p_Regular_Interpolation_Format_body;
		}

		public Regular_Interpolation_Format () { }

		// Copy constructor

		public Regular_Interpolation_Format (Regular_Interpolation_Format p_Regular_Interpolation_Format) : base (p_Regular_Interpolation_Format.id, p_Regular_Interpolation_Format.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_Regular_Interpolation_Format.appInfo;
			switch ((production_kind) p_Regular_Interpolation_Format.kind)
			{
				case production_kind.g_Regular_Interpolation_Format_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_colon = (p_Regular_Interpolation_Format.m_colon != null) ? new SyntaxTreeToken (p_Regular_Interpolation_Format.m_colon) : null) != null) m_colon.parent = this;
					if ((children [1] = m_Regular_Interpolation_Format_body = (p_Regular_Interpolation_Format.m_Regular_Interpolation_Format_body != null) ? new Regular_Interpolation_Format_body (p_Regular_Interpolation_Format.m_Regular_Interpolation_Format_body) : null) != null) m_Regular_Interpolation_Format_body.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "Regular_Interpolation_Format" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new Regular_Interpolation_Format (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_colon?.Dispose ();
			m_Regular_Interpolation_Format_body?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule Regular-Interpolation-Format

		// Content changing function(s) associated with production(s) of syntax rule Regular-Interpolation-Format

		//
		// Content changing function associated with following production(s)
		// Regular-Interpolation-Format -> ':' Regular-Interpolation-Format-body

		//

		public void change(SyntaxTreeToken p_token, Regular_Interpolation_Format_body p_Regular_Interpolation_Format_body)
		{
			_init ();
			this.kind = (uint) production_kind.g_Regular_Interpolation_Format_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_colon = p_token;
			children [1] = m_Regular_Interpolation_Format_body = p_Regular_Interpolation_Format_body;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule Regular-Interpolation-Format
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_colon != null) && m_colon.checkInclusion (element) ||
				(m_Regular_Interpolation_Format_body != null) && m_Regular_Interpolation_Format_body.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule Regular-Interpolation-Format

		//
		// emit production tree node associated with any production of syntax rule Regular-Interpolation-Format
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_Regular_Interpolation_Format_1:
					// emit syntax tree node associated with production
					// Regular-Interpolation-Format: ':' Regular-Interpolation-Format-body

					s += m_colon.Emit (depth - 1);
					s += " ";
					s += m_Regular_Interpolation_Format_body.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule Regular-Interpolation-Format
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "Regular_Interpolation_Format (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_Regular_Interpolation_Format_1:
					// emit syntax tree node associated with production
					// Regular-Interpolation-Format: ':' Regular-Interpolation-Format-body

					s += "colon";
					s += ' ';
					s += m_Regular_Interpolation_Format_body.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule Regular-Interpolation-Format

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule Regular-Interpolation-Format with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			Regular_Interpolation_Format.production_kind kind = (Regular_Interpolation_Format.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case Regular_Interpolation_Format.production_kind.g_Regular_Interpolation_Format_1:
					// traverse syntax tree node associated with production
					// Regular-Interpolation-Format: ':' Regular-Interpolation-Format-body

						m_colon.Visit (visitor, appData);
						m_Regular_Interpolation_Format_body.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_colon?.reparent (this);
			m_Regular_Interpolation_Format_body?.reparent (this);
		}

		//
		// initialize object associated with syntax rule Regular-Interpolation-Format
		//

		public void _init ()
		{
			m_colon = null;
			m_Regular_Interpolation_Format_body = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule Regular-Interpolation-Format

		// counter of all nodes associated with syntax rule Regular-Interpolation-Format
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule Regular-Interpolation-Format
		[DataMember (Name = "m_colon")] public SyntaxTreeToken m_colon { get; private set; }
		[DataMember (Name = "m_Regular_Interpolation_Format_body")] public Regular_Interpolation_Format_body m_Regular_Interpolation_Format_body { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule Regular-Interpolation-Format

		// delegate function (callback) prototype associated with syntax rule Regular-Interpolation-Format
		public delegate bool Regular_Interpolation_Format_Callback (SyntaxTreeCallbackReason reason, Regular_Interpolation_Format.production_kind kind, Regular_Interpolation_Format p_Regular_Interpolation_Format);

		// event associated with syntax rule Regular-Interpolation-Format
		public event Regular_Interpolation_Format_Callback Regular_Interpolation_Format_Event;

		// event trigger associated with syntax rule Regular-Interpolation-Format
		public bool Raise_Regular_Interpolation_Format_Event (SyntaxTreeCallbackReason reason, Regular_Interpolation_Format.production_kind kind, Regular_Interpolation_Format p_Regular_Interpolation_Format)
		{
			bool? status = Regular_Interpolation_Format_Event?.Invoke (reason, kind, p_Regular_Interpolation_Format);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule Regular-Interpolation-Format
		//
		// traverse syntax tree node associated with any production of syntax rule Regular-Interpolation-Format
		//

		public void Traverse (Regular_Interpolation_Format p_Regular_Interpolation_Format)
		{
			if (p_Regular_Interpolation_Format.isLocked())
				return;
			p_Regular_Interpolation_Format.dolock();
			Regular_Interpolation_Format.production_kind kind = (Regular_Interpolation_Format.production_kind) p_Regular_Interpolation_Format.kind;
			p_Regular_Interpolation_Format.turn_reset ();
			if (Raise_Regular_Interpolation_Format_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_Regular_Interpolation_Format))
			switch (kind)
			{
				case Regular_Interpolation_Format.production_kind.g_Regular_Interpolation_Format_1:
					// traverse syntax tree node associated with production
					// Regular-Interpolation-Format: ':' Regular-Interpolation-Format-body

					if (Raise_Regular_Interpolation_Format_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_Regular_Interpolation_Format))
						Traverse (p_Regular_Interpolation_Format.m_Regular_Interpolation_Format_body);
					p_Regular_Interpolation_Format.turn_inc ();
					Raise_Regular_Interpolation_Format_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_Regular_Interpolation_Format);
				break;
			}
			Raise_Regular_Interpolation_Format_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_Regular_Interpolation_Format);
			p_Regular_Interpolation_Format.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule Regular-Interpolation-Format
		//

		public void TraverseCommon (Regular_Interpolation_Format p_Regular_Interpolation_Format)
		{
			Regular_Interpolation_Format.production_kind kind = (Regular_Interpolation_Format.production_kind) p_Regular_Interpolation_Format.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_Regular_Interpolation_Format))
			switch (kind)
			{
				case Regular_Interpolation_Format.production_kind.g_Regular_Interpolation_Format_1:
					// traverse syntax tree node associated with production
					// Regular-Interpolation-Format: ':' Regular-Interpolation-Format-body

						TraverseCommon (p_Regular_Interpolation_Format.m_colon);
						TraverseCommon (p_Regular_Interpolation_Format.m_Regular_Interpolation_Format_body);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_Regular_Interpolation_Format);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule Regular-Interpolation-Format

		//
		// create syntax tree node associated with production
		// Regular-Interpolation-Format: ':' Regular-Interpolation-Format-body

		//

		public Regular_Interpolation_Format Regular_Interpolation_Format_1 (SyntaxTreeToken p_token, Regular_Interpolation_Format_body p_Regular_Interpolation_Format_body)
		{
			Regular_Interpolation_Format p_Regular_Interpolation_Format_ref = new Regular_Interpolation_Format(p_token, p_Regular_Interpolation_Format_body);
			p_token.parent = p_Regular_Interpolation_Format_ref;
			p_Regular_Interpolation_Format_body.parent = p_Regular_Interpolation_Format_ref;
			Raise_Regular_Interpolation_Format_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, Regular_Interpolation_Format.production_kind.g_Regular_Interpolation_Format_1, p_Regular_Interpolation_Format_ref);
			return p_Regular_Interpolation_Format_ref;
		}
		#endregion
	};
}
